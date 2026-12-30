import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { TrainsApiService } from '../../../../api-services/trains/trains-api.service';
import { ListTrainsQueryDto, ListTrainsRequest } from '../../../../api-services/trains/trains-api.model';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { TrainDialogData, TrainUpsertComponent } from './train-upsert/train-upsert.component';

/**
 * Admin list of trains (route /admin/trains): search, paging, create/edit in a dialog, delete with confirmation.
 */
@Component({
  selector: 'app-trains',
  standalone: false,
  templateUrl: './trains.component.html',
  styleUrl: './trains.component.scss',
})
export class TrainsComponent
  extends BaseListPagedComponent<ListTrainsQueryDto, ListTrainsRequest>
  implements OnInit {
  private api = inject(TrainsApiService);
  private dialog = inject(MatDialog);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  displayedColumns: string[] = ['number', 'name', 'wagons', 'seats', 'actions'];

  constructor() {
    super();
    this.request = new ListTrainsRequest();
  }

  ngOnInit(): void {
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
        console.error('Load trains error:', err);
        this.stopLoading(this.translate.instant('TRAINS.MESSAGES.ERROR_LOAD_LIST'));
      },
    });
  }

  // === Search ===

  onSearchChange(searchTerm: string): void {
    this.request.search = searchTerm;
    this.request.paging.page = 1; // a new search starts from the first page
    this.loadPagedData();
  }

  // === CRUD ===

  onCreate(): void {
    this.openDialog({ mode: 'create' }, 'TRAINS.MESSAGES.CREATED');
  }

  onEdit(train: ListTrainsQueryDto): void {
    this.openDialog({ mode: 'edit', trainId: train.id }, 'TRAINS.MESSAGES.UPDATED');
  }

  private openDialog(data: TrainDialogData, successKey: string): void {
    const dialogRef = this.dialog.open(TrainUpsertComponent, {
      width: '500px',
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

  onDelete(train: ListTrainsQueryDto): void {
    // Confirmation modal (required for irreversible actions)
    this.dialogHelper.confirmDelete(`${train.number} – ${train.name}`).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(train);
      }
    });
  }

  private performDelete(train: ListTrainsQueryDto): void {
    this.startLoading();

    this.api.delete(train.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('TRAINS.MESSAGES.DELETED', { number: train.number }));
        this.loadPagedData();
      },
      error: (err) => {
        console.error('Delete train error:', err);
        this.stopLoading();
        this.toaster.error(getErrorMessage(err) || this.translate.instant('TRAINS.MESSAGES.ERROR_DELETE'));
      },
    });
  }
}
