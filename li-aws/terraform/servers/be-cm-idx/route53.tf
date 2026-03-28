# THESAURUS URL

locals {
  thesaurus_ip = try(tostring(aws_instance.be_cm_idx[0].private_ip), "1.2.3.4")
}

module "route53_record_thesaurus" {
  source = "../../modules/route53/record"
  record = {
    zone_id = var.instance.dns_zones.private
    name    = "thesaurus.int.${var.instance.env.names.short}"
    type    = "A"
    ttl     = "300"
    records = [local.thesaurus_ip]
  }

  depends_on = [
    aws_instance.be_cm_idx[0]
  ]
}

resource "aws_route53_record" "be_cm_idx" {
  count   = var.instance.count
  zone_id = var.instance.dns_zones.private
  name    = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}.${var.instance.env.domains.private}"
  type    = "A"
  ttl     = "300"
  records = [aws_instance.be_cm_idx[count.index].private_ip]
}

resource "aws_route53_record" "be_cm_idx_server" {
  count   = var.instance.count
  zone_id = var.instance.dns_zones.public
  name    = "contentmanager${count.index + 1}.${var.instance.env.domains.public}"
  type    = "CNAME"
  ttl     = "300"
  records = [var.instance.alb.dns_name]
}

