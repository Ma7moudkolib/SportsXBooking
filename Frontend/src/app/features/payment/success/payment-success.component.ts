import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PaymentService } from '../../../core/services/payment.service';

type State = 'loading' | 'success' | 'failed';

@Component({
  selector: 'app-payment-success.component',
  imports: [RouterLink],
  templateUrl: './payment-success.component.html',
  styleUrl: './payment-success.component.css',
})
export class PaymentSuccessComponent {
  private route = inject(ActivatedRoute);
  private payments = inject(PaymentService);

  state = signal<State>('loading');
  message = signal('');

  ngOnInit() {
    // PayPal appends ?token=<orderId>&PayerID=...
    const orderId = this.route.snapshot.queryParamMap.get('token');
    if (!orderId) {
      this.fail('Missing payment reference.');
      return;
    }

    this.payments.capture(orderId).subscribe({
      next: res => res.success ? this.state.set('success') : this.fail(res.message),
      error: err => this.fail(err.error?.message ?? 'We could not confirm your payment.')
    });
  }

  private fail(msg: string) {
    this.message.set(msg);
    this.state.set('failed');
  }
}
