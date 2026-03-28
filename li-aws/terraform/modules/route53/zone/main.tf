resource "aws_route53_zone" "public" {
  name    = var.public_zone.name
  comment = var.public_zone.comment

  lifecycle {
    prevent_destroy = false
  }

  tags = {
    Name = var.public_zone.name
  }
}
