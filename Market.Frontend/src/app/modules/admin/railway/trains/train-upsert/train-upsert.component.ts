import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import { TrainsApiService } from '../../../../../api-services/trains/trains-api.service';
import { GetTrainByIdQueryDto, UpsertTrainCommand } from '../../../../../api-services/trains/trains-api.model';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { applyServerErrors } from '../../../../../core/forms/server-errors';

export interface TrainDialogData {
  mode: 'create' | 'edit';
  trainId?: number;
}

/** Typed train form */
interface TrainForm {
  number: FormControl<string>;
  name: FormControl<string>;
}

/** Same as TrainEntity.Constraints on the backend */
const NUMBER_MAX_LENGTH = 20;
const NAME_MAX_LENGTH = 100;

@Component({
  selector: 'app-train-upsert',
  standalone: false,
  templateUrl: './train-upsert.component.html',
  styleUrl: './train-upsert.component.scss',
})
export class TrainUpsertComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<TrainUpsertComponent>);
  private data = inject<TrainDialogData>(MAT_DIALOG_DATA);
  private api = inject(TrainsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly numberMaxLength = NUMBER_MAX_LENGTH;
  readonly nameMaxLength = NAME_MAX_LENGTH;

  form?: FormGroup<TrainForm>;
  isLoading = false;
  errorMessage: string | null = null;
  isEditMode = false;

  ngOnInit(): void {
    this.isEditMode = this.data.mode === 'edit';

    if (this.isEditMode && this.data.trainId) {
      this.loadTrain(this.data.trainId);
    } else {
      this.form = this.createForm();
    }
  }

  private createForm(train?: GetTrainByIdQueryDto): FormGroup<TrainForm> {
    return new FormGroup<TrainForm>({
      number: new FormControl(train?.number ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(NUMBER_MAX_LENGTH)]
      }),
      name: new FormControl(train?.name ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.minLength(2), Validators.maxLength(NAME_MAX_LENGTH)]
      }),
    });
  }

  private loadTrain(id: number): void {
    this.isLoading = true;

    this.api.getById(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (train) => {
        this.form = this.createForm(train);
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Load train error:', err);
        this.toaster.error(this.translate.instant('TRAINS.MESSAGES.ERROR_LOAD'));
        this.dialogRef.close(false);
      }
    });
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
    const command: UpsertTrainCommand = {
      number: form.controls.number.value.trim(),
      name: form.controls.name.value.trim()
    };

    this.isLoading = true;
    this.errorMessage = null;

    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.data.trainId!, command)
      : this.api.create(command);

    request$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.dialogRef.close(true), // the list shows the success message
      error: (err) => {
        this.isLoading = false;
        // field errors go to mat-error, the general message (e.g. 409 duplicate number) to the banner
        this.errorMessage = applyServerErrors(form, err);
        console.error('Save train error:', err);
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
