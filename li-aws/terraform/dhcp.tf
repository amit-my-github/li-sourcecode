# DHCP OPTIONS
module "dhcp" {
  source = "../modules/dhcp"

  dhcp_options = {
    vpc_id              = var.env.vpc_id
    domain_name         = "${var.env.domains.private} ${var.env.region}.compute.internal"
    domain_name_servers = var.env.domain_name_servers
    ntp_servers         = var.env.ntp_servers

    tags = {
      Name        = "DHCP options for ${var.env.names.full}"
      Environment = var.env.names.full
    }
  }
}
