resource "aws_route53_resolver_endpoint" "wk_domain_dns_endpoint" {
  name      = "wk_domain_dns_endpoint"
  direction = "OUTBOUND"

  
 security_group_ids = [ module.sg_dmz.id ]


  ip_address {
    subnet_id = var.env.subnets.dmz[0]
  }

  ip_address {
    subnet_id = var.env.subnets.dmz[1]
  }
 
}



# Rules

resource "aws_route53_resolver_rule" "fwd_rainier" {
  domain_name          = "wkrainier.com"
  name                 = "rainier-tf"
  rule_type            = "FORWARD"
  resolver_endpoint_id = aws_route53_resolver_endpoint.wk_domain_dns_endpoint.id

  target_ip {
    ip = "10.233.70.19"
  }
  target_ip {
    ip = "10.236.48.118"
  }

}

# VPC ASSOCIATION
resource "aws_route53_resolver_rule_association" "vpc_associate" {
  resolver_rule_id = aws_route53_resolver_rule.fwd_rainier.id
  vpc_id           = var.env.vpc_id
}




resource "aws_route53_resolver_rule" "fwd_wkglobal" {
  domain_name          = "wkglobal.com"
  name                 = "wkglobal-tf"
  rule_type            = "FORWARD"
  resolver_endpoint_id = aws_route53_resolver_endpoint.wk_domain_dns_endpoint.id

  target_ip {
    ip = "10.233.70.19"
  }
  target_ip {
    ip = "10.236.48.118"
  }

}

# VPC ASSOCIATION
resource "aws_route53_resolver_rule_association" "vpc_associate_wkglobal" {
  resolver_rule_id = aws_route53_resolver_rule.fwd_wkglobal.id
  vpc_id           = var.env.vpc_id
}

resource "aws_route53_resolver_rule" "fwd_wolterskluwer" {
  domain_name          = "wolterskluwer.com"
  name                 = "wolterskluwer-tf"
  rule_type            = "FORWARD"
  resolver_endpoint_id = aws_route53_resolver_endpoint.wk_domain_dns_endpoint.id

  target_ip {
    ip = "10.233.70.19"
  }
  target_ip {
    ip = "10.236.48.118"
  }

}

# VPC ASSOCIATION
resource "aws_route53_resolver_rule_association" "vpc_associate_wk" {
  resolver_rule_id = aws_route53_resolver_rule.fwd_wolterskluwer.id
  vpc_id           = var.env.vpc_id
}