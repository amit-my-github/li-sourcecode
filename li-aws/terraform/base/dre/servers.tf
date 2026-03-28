# BASTION
module "bastion" {
  source = "../bastion"

  instance = {
    ami                         = "ami-054877b7d482f3fd9"
    associate_public_ip_address = false
    disable_api_termination     = false
    env                         = var.env
    hostname                    = "AIENEDRELIASBLE"
    instance_type               = "t3.medium"
    li_hostname                 = "bastion"
  }
}
