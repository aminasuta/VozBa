import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import { WagonsApiService } from '../../../../../api-services/wagons/wagons-api.service';
import { GetWagonByIdQueryDto } from '../../../../../api-services/wagons/wagons-api.model';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { AppValidators } from '../../../../../core/forms/validators';
import { applyServerErrors } from '../../../../../core/forms/server-errors';

export interface WagonDialogData {
  mode: 'create' | 'edit';
  trainId: number;
  wagonId?: number;
  /** Suggested number for a new wagon (last number + 1) */
  suggestedNumber?: number;
}

interface WagonForm {
  number: FormControl<number | null>;
  class: FormControl<number>;
  seatCount: FormControl<number | null>;
}

/** Same as WagonEntity.Constraints on the backend */
const MAX_NUMBER = 30;
const MAX_SEATS = 120;

@Component({
  selector: 'app-wagon-upsert',
  standalone: false,
  templateUrl: './wagon-upsert.component.html',
  styleUrl: './wagon-upsert.component.scss',
})
export class WagonUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<WagonUpsertComponent>);
  private data = inject<WagonDialogData>(MAT_DIALOG_DATA);
  private api = inject(WagonsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly maxNumber = MAX_NUMBER;
  readonly maxSeats = MAX_SEATS;
  readonly classes = [1, 2];

  form?: FormGroup<WagonForm>;
  isLoading = false;
  errorMessage: string | null = null;
  isEditMode = false;
  /** Seat count when the dialog opened (to warn when it is reduced) */
  originalSeatCount: number | null = null;

  ngOnInit(): void {
    this.isEditMode = this.data.mode === 'edit';

    if (this.isEditMode && this.data.wagonId) {
      this.loadWagon(this.data.wagonId);
    } else {
      this.form = this.createForm();
    }
  }

  private createForm(wagon?: GetWagonByIdQueryDto): FormGroup<WagonForm> {
    return new FormGroup<WagonForm>({
      number: new FormControl<number | null>(wagon?.number ?? this.data.suggestedNumber ?? 1,
        [Validators.required, AppValidators.integer, Validators.min(1), Validators.max(MAX_NUMBER)]),
      class: new FormControl<number>(wagon?.class ?? 2,
        { nonNullable: true, validators: [Validators.required] }),
      seatCount: new FormControl<number | null>(wagon?.seatCount ?? 60,
        [Validators.required, AppValidators.integer, Validators.min(1), Validators.max(MAX_SEATS)]),
    });
  }

  private loadWagon(id: number): void {
    this.isLoading = true;

    this.api.getById(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (wagon) => {
        this.originalSeatCount = wagon.seatCount;
        this.form = this.createForm(wagon);
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Load wagon error:', err);
        this.toaster.error(this.translate.instant('WAGONS.MESSAGES.ERROR_LOAD'));
        this.dialogRef.close(false);
      }
    });
  }

  /** True when an existing wagon gets fewer seats (seats with the highest numbers will be removed) */
  get seatsReduced(): boolean {
    const value = this.form?.controls.seatCount.value;
    // != null checks both null and undefined
    return this.isEditMode && this.originalSeatCount !== null && value != null && value < this.originalSeatCount;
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

    // Observable<unknown>: create() and update() return different types, the response is not used
    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.data.wagonId!, { number: v.number!, class: v.class, seatCount: v.seatCount! })
      : this.api.create({ trainId: this.data.trainId, number: v.number!, class: v.class, seatCount: v.seatCount! });

    this.isLoading = true;
    this.errorMessage = null;

    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = applyServerErrors(form, err);
        console.error('Save wagon error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
