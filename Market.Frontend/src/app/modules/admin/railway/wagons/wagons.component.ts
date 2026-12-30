import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { WagonsApiService } from '../../../../api-services/wagons/wagons-api.service';
import { ListWagonsQueryDto, ListWagonsRequest } from '../../../../api-services/wagons/wagons-api.model';
import { TrainsApiService } from '../../../../api-services/trains/trains-api.service';
import { GetTrainByIdQueryDto } from '../../../../api-services/trains/trains-api.model';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { WagonDialogData, WagonUpsertComponent } from './wagon-upsert/wagon-upsert.component';

/**
 * Wagons of one train (route /admin/trains/:trainId/wagons).
 */
@Component({
  selector: 'app-wagons',
  standalone: false,
  templateUrl: './wagons.component.html',
  styleUrl: './wagons.component.scss',
})
export class WagonsComponent
  extends BaseListPagedComponent<ListWagonsQueryDto, ListWagonsRequest>
  implements OnInit {
  private route = inject(ActivatedRoute);
  private api = inject(WagonsApiService);
  private trainsApi = inject(TrainsApiService);
  private dialog = inject(MatDialog);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['number', 'class', 'seats', 'actions'];
  readonly classes = [1, 2];

  trainId!: number;
  train: GetTrainByIdQueryDto | null = null;

  constructor() {
    super();
    this.request = new ListWagonsRequest();
  }

  ngOnInit(): void {
    // trainId comes from the URL: /admin/trains/5/wagons
    this.trainId = Number(this.route.snapshot.paramMap.get('trainId'));
    this.request.trainId = this.trainId;

    // Train number and name for the page title
    this.trainsApi.getById(this.trainId).subscribe({
      next: (train) => this.train = train,
      error: (err) => console.error('Load train error:', err)
    });

    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        console.error('Load wagons error:', err);
        this.stopLoading(this.translate.instant('WAGONS.MESSAGES.ERROR_LOAD_LIST'));
      },
    });
  }

  onClassChange(value: number | null): void {
    this.request.class = value;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onCreate(): void {
    // Suggest the next wagon number (on the current page: last number + 1)
    const maxNumber = this.items.length ? Math.max(...this.items.map(w => w.number)) : 0;
    this.openDialog({ mode: 'create', trainId: this.trainId, suggestedNumber: maxNumber + 1 }, 'WAGONS.MESSAGES.CREATED');
  }

  onEdit(wagon: ListWagonsQueryDto): void {
    this.openDialog({ mode: 'edit', trainId: this.trainId, wagonId: wagon.id }, 'WAGONS.MESSAGES.UPDATED');
  }

  private openDialog(data: WagonDialogData, successKey: string): void {
    const dialogRef = this.dialog.open(WagonUpsertComponent, {
      width: '450px',
      maxWidth: '90vw',
      autoFocus: true,
      data,
    });

    dialogRef.afterClosed().subscribe((success: boolean) => {
      if (success) {
        this.toaster.success(this.translate.instant(successKey));
        this.loadPagedData();
      }
    });
  }

  onDelete(wagon: ListWagonsQueryDto): void {
    const name = this.translate.instant('WAGONS.WAGON_NAME', { number: wagon.number });

    this.dialogHelper.confirmDelete(name).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(wagon);
      }
    });
  }

  private performDelete(wagon: ListWagonsQueryDto): void {
    this.startLoading();

    this.api.delete(wagon.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('WAGONS.MESSAGES.DELETED', { number: wagon.number }));
        this.loadPagedData();
      },
      error: (err) => {
        console.error('Delete wagon error:', err);
        this.stopLoading();
        this.toaster.error(getErrorMessage(err) || this.translate.instant('WAGONS.MESSAGES.ERROR_DELETE'));
      },
    });
  }
}
