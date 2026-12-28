import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PaymentService } from '../../../core/services/payment.service';
import { BookingService } from '../../../core/services/booking.service';
import { Booking } from "../../../models/booking/Booking";
type Method = 'paypal' | 'cash';
@Component({
  selector: 'app-checkout',
  imports: [DatePipe, DecimalPipe, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css',
})
export class Checkout {

   private route = inject(ActivatedRoute);
  private payments = inject(PaymentService);
  private bookings = inject(BookingService);
  private destroyRef = inject(DestroyRef);

  bookingId = Number(this.route.snapshot.paramMap.get('id'));
  booking = signal<Booking | null>(null);
  loading = signal(true);
  processing = signal(false);
  error = signal<string | null>(null);
  method = signal<Method>('paypal');
  cashSubmitted = signal(false);

  remaining = signal(0); // seconds
  expired = computed(() => !!this.booking() && this.remaining() <= 0);
  urgent = computed(() => this.remaining() > 0 && this.remaining() <= 120);
  countdown = computed(() => {
    const s = this.remaining();
    return `${Math.floor(s / 60)}:${(s % 60).toString().padStart(2, '0')}`;
  });

  ngOnInit() {
    this.bookings.getById(this.bookingId).subscribe({
      next: b => {
        this.booking.set(b);
        if (b.status === 'Pending' && b.expiresAt) this.startCountdown(b.expiresAt);
        this.loading.set(false);
      },
      error: () => { this.error.set('Could not load the booking.'); this.loading.set(false); }
    });
  }

  pay() {
    if (this.processing() || this.expired()) return;
    this.processing.set(true);
    this.error.set(null);

    if (this.method() === 'paypal') {
      this.payments.createOrder(this.bookingId).subscribe({
        next: res => { window.location.href = res.approvalUrl; },
        error: err => this.onError(err, 'Could not start the PayPal payment.')
      });
    } else {
      this.payments.payCash(this.bookingId).subscribe({
        next: () => { this.processing.set(false); this.cashSubmitted.set(true); },
        error: err => this.onError(err, 'Could not submit your cash request.')
      });
    }
  }

  private onError(err: any, fallback: string) {
    this.processing.set(false);
    this.error.set(err.error?.detail ?? err.error?.message ?? fallback);
  }

  private startCountdown(expiresAt: string) {
    // EF Core returns DateTimeKind.Unspecified, so the JSON may have no "Z"
    const end = new Date(/Z|[+-]\d\d:\d\d$/.test(expiresAt) ? expiresAt : expiresAt + 'Z').getTime();
    const tick = () => this.remaining.set(Math.max(0, Math.floor((end - Date.now()) / 1000)));
    tick();
    const id = setInterval(tick, 1000);
    this.destroyRef.onDestroy(() => clearInterval(id));
  }
}
