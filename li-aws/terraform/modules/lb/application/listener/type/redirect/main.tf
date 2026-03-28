resource "aws_alb_listener" "listener" {
  load_balancer_arn = var.listener.load_balancer_arn
  port              = var.listener.port
  protocol          = var.listener.protocol

  default_action {
    type = "redirect"
    redirect {
      port        = var.listener.redirect.port
      protocol    = var.listener.redirect.protocol
      status_code = var.listener.redirect.status_code
    }
  }
}
