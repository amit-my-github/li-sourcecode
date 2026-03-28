resource "aws_alb" "nlb" {
  name               = var.nlb.name
  subnets            = var.nlb.subnets
  internal           = var.nlb.internal
  load_balancer_type = "network"

  enable_deletion_protection = true

  tags = {
    Name = var.nlb.name
  }
}
