resource "aws_alb_target_group" "target_group" {
  name                 = var.target_group.name
  port                 = var.target_group.port
  protocol             = var.target_group.protocol
  vpc_id               = var.target_group.vpc_id
  deregistration_delay = var.target_group.deregistration_delay

  lifecycle {
    create_before_destroy = true
  }

  tags = {
    Name = var.target_group.name
  }
}
