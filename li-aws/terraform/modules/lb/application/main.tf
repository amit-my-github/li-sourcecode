resource "aws_alb" "alb" {
  name                       = var.alb.name
  security_groups            = var.alb.security_groups
  subnets                    = var.alb.subnets
  internal                   = var.alb.internal
  load_balancer_type         = "application"
  idle_timeout               = var.alb.idle_timeout
  enable_http2               = var.alb.enable_http2
  enable_deletion_protection = true

  tags = {
    Name = upper(var.alb.name)
  }
}
