# DHCP OPTIONS
resource "aws_vpc_dhcp_options" "dhcp_internal" {
  domain_name         = var.dhcp_options.domain_name
  domain_name_servers = var.dhcp_options.domain_name_servers
  ntp_servers         = var.dhcp_options.ntp_servers

  tags = {
    Name        = var.dhcp_options.tags.Name
    Environment = var.dhcp_options.tags.Environment
  }
}

resource "aws_vpc_dhcp_options_association" "dns_resolver" {
  vpc_id          = var.dhcp_options.vpc_id
  dhcp_options_id = aws_vpc_dhcp_options.dhcp_internal.id
}
