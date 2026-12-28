import { Component, Input, Output, EventEmitter, inject, signal, OnInit} from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Playground } from "../../../models/playground/Playground";
import { BookingService } from '../../../core/services/booking.service';
import { ToastService } from '../../../core/services/toast.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-create-booking-modal',
  imports: [ReactiveFormsModule],
  templateUrl:'./create-booking-modal.component.html',
  styleUrl:'./create-booking-modal.component.css'
})
export class CreateBookingModalComponent implements OnInit {
  @Input({ required: true }) playground!: Playground;
  @Output() close = new EventEmitter<void>();

  private fb             = inject(FormBuilder);
  private bookingService = inject(BookingService);
  private toast          = inject(ToastService);
  private router = inject(Router);

  form!: FormGroup;
  loading = signal(false);
  error   = signal<string | null>(null);
  today   = new Date().toISOString().split('T')[0];

  estimatedTotal = signal(0);

  ngOnInit() {
    this.form = this.fb.group({
      date:      [this.today, Validators.required],
      startTime: ['10:00',    Validators.required],
      hours:     [1]
    });

    this.form.valueChanges.subscribe(v => {
      this.estimatedTotal.set((v.hours ?? 1) * this.playground.pricePerHour);
    });
    this.estimatedTotal.set(this.playground.pricePerHour);
  }

  submit() {
    this.form.markAllAsTouched();
  if (this.form.invalid) return;

  this.loading.set(true);
  this.error.set(null);
  const { date, startTime, hours } = this.form.value;
  const start = new Date(`${date}T${startTime}:00`);
  const end   = new Date(start.getTime() + hours * 3600 * 1000);

  this.bookingService.create({
    playgroundId: this.playground.id,
    startTime:    start.toISOString(),
    endTime:      end.toDateString(),
  }).subscribe({
    next: booking => {
      this.loading.set(false);
      this.toast.show('Booking created. Complete your payment to confirm it.', 'success');
      this.close.emit();
      this.router.navigate(['/bookings', booking.id, 'checkout']);
    },
    error: err => {
      this.loading.set(false);
      this.error.set(err.error?.detail ?? err.error?.message
        ?? 'Failed to create booking. Please try again.');
    }
  });
  }

  onClose(event: MouseEvent) {
    if ((event.target as HTMLElement).classList.contains('modal-overlay')) {
      this.close.emit();
    }
  }
}
