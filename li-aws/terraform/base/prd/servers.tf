# BASTION
module "bastion" {
  source = "../bastion"

  instance = {
    ami                         = "ami-02881a14537ebf602"
    associate_public_ip_address = false
    disable_api_termination     = false
    env                         = var.env
    hostname                    = "AIENEPRDLIASBLE"
    instance_type               = "t3.medium"
    li_hostname                 = "bastion"
  }
}
