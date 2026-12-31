import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { DeparturesApiService } from '../../../../api-services/departures/departures-api.service';
import { ListDeparturesQueryDto, ListDeparturesRequest } from '../../../../api-services/departures/departures-api.model';
import { StationsApiService } from '../../../../api-services/stations/stations-api.service';
import { ListStationsQueryDto, ListStationsRequest } from '../../../../api-services/stations/stations-api.model';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { DepartureDialogData, DepartureUpsertComponent } from './departure-upsert/departure-upsert.component';

/**
 * Timetable for the admin (route /admin/departures): filters by stations and date, paging,
 * create/edit in a dialog, delete with confirmation.
 */
@Component({
  selector: 'app-departures',
  standalone: false,
  templateUrl: './departures.component.html',
  styleUrl: './departures.component.scss',
})
export class DeparturesComponent
  extends BaseListPagedComponent<ListDeparturesQueryDto, ListDeparturesRequest>
  implements OnInit {
  private api = inject(DeparturesApiService);
  private stationsApi = inject(StationsApiService);
  private dialog = inject(MatDialog);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['date', 'time', 'route', 'train', 'price', 'actions'];

  stations: ListStationsQueryDto[] = [];
  /** Day chosen in the date filter (null = all days) */
  selectedDate: Date | null = null;

  constructor() {
    super();
    this.request = new ListDeparturesRequest();
  }

  ngOnInit(): void {
    const stationsRequest = new ListStationsRequest();
    stationsRequest.paging = { ...allItemsPaging };
    this.stationsApi.list(stationsRequest).subscribe({
      next: (res) => this.stations = res.items,
      error: (err) => console.error('Load stations error:', err)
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
        console.error('Load departures error:', err);
        this.stopLoading(this.translate.instant('DEPARTURES.MESSAGES.ERROR_LOAD_LIST'));
      },
    });
  }

  // === Filters ===

  onFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onDateChange(date: Date | null): void {
    this.selectedDate = date;
    if (date) {
      // the whole chosen day in local time, sent as UTC
      const start = new Date(date.getFullYear(), date.getMonth(), date.getDate());
      const end = new Date(start);
      end.setDate(end.getDate() + 1);
      this.request.departureFromUtc = start.toISOString();
      this.request.departureToUtc = end.toISOString();
    } else {
      this.request.departureFromUtc = null;
      this.request.departureToUtc = null;
    }
    this.onFilterChange();
  }

  clearFilters(): void {
    this.request.fromStationId = null;
    this.request.toStationId = null;
    this.onDateChange(null);
  }

  get hasFilters(): boolean {
    return !!(this.request.fromStationId || this.request.toStationId || this.selectedDate);
  }

  // === CRUD ===

  onCreate(): void {
    this.openDialog({ mode: 'create' }, 'DEPARTURES.MESSAGES.CREATED');
  }

  onEdit(d: ListDeparturesQueryDto): void {
    this.openDialog({ mode: 'edit', departureId: d.id }, 'DEPARTURES.MESSAGES.UPDATED');
  }

  private openDialog(data: DepartureDialogData, successKey: string): void {
    const dialogRef = this.dialog.open(DepartureUpsertComponent, {
      width: '560px',
      maxWidth: '95vw',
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

  onDelete(d: ListDeparturesQueryDto): void {
    const name = `${d.trainNumber}: ${d.fromStationName} – ${d.toStationName}`;

    this.dialogHelper.confirmDelete(name).subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(d);
      }
    });
  }

  private performDelete(d: ListDeparturesQueryDto): void {
    this.startLoading();

    this.api.delete(d.id).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('DEPARTURES.MESSAGES.DELETED'));
        this.loadPagedData();
      },
      error: (err) => {
        console.error('Delete departure error:', err);
        this.stopLoading();
        this.toaster.error(getErrorMessage(err) || this.translate.instant('DEPARTURES.MESSAGES.ERROR_DELETE'));
      },
    });
  }
}
