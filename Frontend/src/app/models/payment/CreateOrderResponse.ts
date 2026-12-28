// payment/payment.models.ts

export interface CreateOrderResponse {
  orderId: string;
  approvalUrl: string;
}
