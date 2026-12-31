import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin, Observable, of } from 'rxjs';
import { DeparturesApiService } from '../../../../../api-services/departures/departures-api.service';
import { GetDepartureByIdQueryDto, UpsertDepartureCommand } from '../../../../../api-services/departures/departures-api.model';
import { StationsApiService } from '../../../../../api-services/stations/stations-api.service';
import { ListStationsQueryDto, ListStationsRequest } from '../../../../../api-services/stations/stations-api.model';
import { TrainsApiService } from '../../../../../api-services/trains/trains-api.service';
import { ListTrainsQueryDto, ListTrainsRequest } from '../../../../../api-services/trains/trains-api.model';
import { allItemsPaging } from '../../../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { AppValidators, CrossFieldErrorStateMatcher } from '../../../../../core/forms/validators';
import { applyServerErrors } from '../../../../../core/forms/server-errors';

export interface DepartureDialogData {
  mode: 'create' | 'edit';
  departureId?: number;
}

interface DepartureForm {
  trainId: FormControl<number | null>;
  fromStationId: FormControl<number | null>;
  toStationId: FormControl<number | null>;
  date: FormControl<Date | null>;
  departureTime: FormControl<string>;
  arrivalTime: FormControl<string>;
  price: FormControl<number | null>;
}


const TIME_PATTERN = /^([01]\d|2[0-3]):[0-5]\d$/;
const MAX_PRICE = 1000;


function differentStations(group: AbstractControl): ValidationErrors | null {
  const from = group.get('fromStationId')?.value;
  const to = group.get('toStationId')?.value;
  return from && to && from === to ? { sameStations: true } : null;
}

function combine(date: Date, time: string): Date {
  const [h, m] = time.split(':').map(Number);
  return new Date(date.getFullYear(), date.getMonth(), date.getDate(), h, m);
}


function toTime(d: Date): string {
  return `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
}

@Component({
  selector: 'app-departure-upsert',
  standalone: false,
  templateUrl: './departure-upsert.component.html',
  styleUrl: './departure-upsert.component.scss',
})
export class DepartureUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<DepartureUpsertComponent>);
  private data = inject<DepartureDialogData>(MAT_DIALOG_DATA);
  private api = inject(DeparturesApiService);
  private stationsApi = inject(StationsApiService);
  private trainsApi = inject(TrainsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  
  readonly sameStationsMatcher = new CrossFieldErrorStateMatcher('sameStations');
  readonly today = new Date();

  stations: ListStationsQueryDto[] = [];
  trains: ListTrainsQueryDto[] = [];

  form?: FormGroup<DepartureForm>;
  isLoading = false;
  errorMessage: string | null = null;
  isEditMode = false;

  ngOnInit(): void {
    this.isEditMode = this.data.mode === 'edit';
    this.isLoading = true;

    const stationsRequest = new ListStationsRequest();
    stationsRequest.paging = { ...allItemsPaging };
    const trainsRequest = new ListTrainsRequest();
    trainsRequest.paging = { ...allItemsPaging };

    const departure$: Observable<GetDepartureByIdQueryDto | null> =
      this.isEditMode && this.data.departureId ? this.api.getById(this.data.departureId) : of(null);

   
    forkJoin({
      stations: this.stationsApi.list(stationsRequest),
      trains: this.trainsApi.list(trainsRequest),
      departure: departure$
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ stations, trains, departure }) => {
          this.stations = stations.items;
          this.trains = trains.items;
          this.form = this.createForm(departure);
          this.isLoading = false;
        },
        error: (err) => {
          console.error('Load departure form error:', err);
          this.toaster.error(this.translate.instant('DEPARTURES.MESSAGES.ERROR_LOAD'));
          this.dialogRef.close(false);
        }
      });
  }

  private createForm(d: GetDepartureByIdQueryDto | null): FormGroup<DepartureForm> {
    const departureAt = d ? new Date(d.departureAtUtc) : null;
    const arrivalAt = d ? new Date(d.arrivalAtUtc) : null;

    return new FormGroup<DepartureForm>({
      trainId: new FormControl<number | null>(d?.trainId ?? null, [Validators.required]),
      fromStationId: new FormControl<number | null>(d?.fromStationId ?? null, [Validators.required]),
      toStationId: new FormControl<number | null>(d?.toStationId ?? null, [Validators.required]),
      date: new FormControl<Date | null>(
        departureAt ? new Date(departureAt.getFullYear(), departureAt.getMonth(), departureAt.getDate()) : null,
        [Validators.required]),
      departureTime: new FormControl(departureAt ? toTime(departureAt) : '', {
        nonNullable: true, validators: [Validators.required, Validators.pattern(TIME_PATTERN)]
      }),
      arrivalTime: new FormControl(arrivalAt ? toTime(arrivalAt) : '', {
        nonNullable: true, validators: [Validators.required, Validators.pattern(TIME_PATTERN)]
      }),
      price: new FormControl<number | null>(d?.price ?? null,
        [Validators.required, Validators.min(0.01), Validators.max(MAX_PRICE), AppValidators.maxDecimals(2)]),
    }, { validators: differentStations });
  }

 
  get arrivesNextDay(): boolean {
    const v = this.form?.getRawValue();
    if (!v || !TIME_PATTERN.test(v.departureTime) || !TIME_PATTERN.test(v.arrivalTime)) {
      return false;
    }
    return v.arrivalTime <= v.departureTime;
  }

  onSubmit(): void {
    if (!this.form || this.isLoading) {
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const form = this.form;
    const v = form.getRawValue();

    const departureAt = combine(v.date!, v.departureTime);
    const arrivalAt = combine(v.date!, v.arrivalTime);
    if (arrivalAt <= departureAt) {
      arrivalAt.setDate(arrivalAt.getDate() + 1); 
    }

    const command: UpsertDepartureCommand = {
      trainId: v.trainId!,
      fromStationId: v.fromStationId!,
      toStationId: v.toStationId!,
     
      departureAtUtc: departureAt.toISOString(),
      arrivalAtUtc: arrivalAt.toISOString(),
      price: v.price!,
    };

    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.data.departureId!, command)
      : this.api.create(command);

    this.isLoading = true;
    this.errorMessage = null;

    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Save departure error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
