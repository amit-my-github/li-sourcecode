# BASTION
module "bastion" {
  source = "../bastion"

  instance = {
    ami                         = "ami-0bc3bcf783305c413"
    associate_public_ip_address = true
    disable_api_termination     = false
    env                         = var.env
    hostname                    = "AIENETSTLIASBLE"
    instance_type               = "t3.medium"
    li_hostname                 = "bastion"
  }
}
