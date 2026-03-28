output "sn_private" {
  value = [
    aws_subnet.sn_private_a, aws_subnet.sn_private_b
  ]
}

output "sn_public" {
  value = [
    aws_subnet.sn_public_a, aws_subnet.sn_public_b
  ]
}
