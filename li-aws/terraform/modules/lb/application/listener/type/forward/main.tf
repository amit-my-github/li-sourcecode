resource "aws_alb_listener" "listener" {
  load_balancer_arn = var.listener.load_balancer_arn
  port              = var.listener.port
  protocol          = var.listener.protocol

  default_action {
    target_group_arn = var.listener.target_group_arn
    type             = "forward"
  }

}
