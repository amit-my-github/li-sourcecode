resource "aws_alb_listener" "listener" {
  load_balancer_arn = var.listener.load_balancer_arn
  port              = var.listener.port
  protocol          = var.listener.protocol

  default_action {
    type = "fixed-response"
    fixed_response {
      content_type = var.listener.default_action.content_type
      message_body = var.listener.default_action.message_body
      status_code  = var.listener.default_action.status_code
    }
  }
}
