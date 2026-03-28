output "packer_security_group_id" {
  value = module.sg_packer.id
}

output "instance_id" {
  value = aws_instance.bastion.id
}

output "sg_bastion" {
  value = module.sg_bastion
}

output "private_ip" {
  value = aws_instance.bastion.private_ip
}
