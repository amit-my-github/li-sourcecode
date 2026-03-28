resource "aws_alb_target_group" "target_group" {
  name                 = var.target_group.name
  port                 = var.target_group.port
  protocol             = var.target_group.protocol
  vpc_id               = var.target_group.vpc_id
  deregistration_delay = var.target_group.deregistration_delay

  lifecycle {
    create_before_destroy = true
  }

  stickiness {
    type            = var.target_group.stickiness.type
    cookie_duration = var.target_group.stickiness.cookie_duration
    enabled         = var.target_group.stickiness.enabled
  }

  health_check {
    path     = var.target_group.health_check_path
    port     = var.target_group.health_check_port
    matcher  = var.target_group.health_check_matcher
    protocol = var.target_group.health_check_protocol
    interval = var.target_group.health_check_interval
    timeout  = var.target_group.health_check_timeout
  }

  tags = {
    Name = var.target_group.name
  }
}
