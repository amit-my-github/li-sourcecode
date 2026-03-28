resource "aws_route53_record" "be_cm_vw" {
  count   = var.instance.count
  zone_id = var.instance.dns_zones.private
  name    = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}.${var.instance.env.domains.private}"
  type    = "A"
  ttl     = "300"
  records = [aws_instance.be_cm_vw[count.index].private_ip]
}

resource "aws_route53_record" "be_cm_vw_server" {
  count   = var.instance.count
  zone_id = var.instance.dns_zones.public
  name    = "contentviewer${count.index + 1}.${var.instance.env.domains.public}"
  type    = "CNAME"
  ttl     = "300"
  records = [var.instance.alb.dns_name]
}
