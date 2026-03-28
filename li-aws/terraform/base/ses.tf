resource "aws_ses_domain_identity" "ses" {
  domain = var.env.domains.mail
}

resource "aws_ses_domain_mail_from" "mail_from" {
  domain           = aws_ses_domain_identity.ses.domain
  mail_from_domain = "bounce.${aws_ses_domain_identity.ses.domain}"
}

resource "aws_route53_record" "domain-identity-records" {
  zone_id = module.route53_zone.id
  name    = "_amazonses.${var.env.domains.mail}"
  type    = "TXT"
  ttl     = "600"

  records = [
    aws_ses_domain_identity.ses.verification_token,
  ]
}

# DKIM
resource "aws_ses_domain_dkim" "dkim" {
  domain = var.env.domains.mail
}

resource "aws_route53_record" "dkim-records" {
  count   = 3
  zone_id = module.route53_zone.id
  name    = "${element(aws_ses_domain_dkim.dkim.dkim_tokens, count.index)}._domainkey.${var.env.domains.mail}"
  type    = "CNAME"
  ttl     = "600"

  records = [
    "${element(aws_ses_domain_dkim.dkim.dkim_tokens, count.index)}.dkim.amazonses.com",
  ]
}
