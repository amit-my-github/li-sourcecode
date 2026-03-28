resource "aws_security_group" "group" {

  vpc_id      = var.security_group.vpc_id
  name        = var.security_group.name
  description = var.security_group.description

  egress {
    protocol    = "-1"
    from_port   = 0
    to_port     = 0
    cidr_blocks = ["0.0.0.0/0"]
  }

  tags = {
    Name = var.security_group.tag_name
  }

  # lifecycle {
  #   create_before_destroy = true
  # }

}
