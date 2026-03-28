resource "aws_alb_listener" "secure_listener" {
  load_balancer_arn = var.listener.load_balancer_arn
  port              = var.listener.port
  protocol          = var.listener.protocol
  certificate_arn   = var.listener.certificate_arn
  ssl_policy        = var.listener.ssl_policy

  default_action {
    target_group_arn = var.listener.target_group_arn
    type             = "forward"
  }
}
