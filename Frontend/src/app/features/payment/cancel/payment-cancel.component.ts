// payment/cancel/payment-cancel.component.ts
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-payment-cancel',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section class="result">
      <h2>Payment cancelled</h2>
      <p>No money was taken. Your booking is still pending.</p>
      <a routerLink="/my-bookings">Back to My Bookings</a>
    </section>
  `
})
export class PaymentCancelComponent {}