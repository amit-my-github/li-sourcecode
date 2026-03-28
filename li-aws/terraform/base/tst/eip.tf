# BASTION ELASTIC IP
resource "aws_eip" "bastion_eip" {
  vpc = true
  tags = {
    Name        = "eip-bastion-${var.env.names.single}"
    Environment = var.env.names.full
  }
}

resource "aws_eip_association" "bastion_eip_assoc" {
  instance_id   = module.bastion.instance_id
  allocation_id = aws_eip.bastion_eip.id
}
