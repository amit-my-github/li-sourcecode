# PRIVATE ZONES
resource "aws_route53_zone" "private" {
  name    = var.private_zone.name
  comment = var.private_zone.comment
  vpc {
    vpc_id     = var.private_zone.vpc_id
    vpc_region = var.private_zone.vpc_region
  }

  tags = {
    Name = var.private_zone.name
  }

}
