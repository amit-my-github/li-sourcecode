exec msdb.dbo.rds_restore_database @restore_db_name='LI_SESSION',@s3_arn_to_restore_from='arn:aws:s3:::li-aws-w/backups/mssql/fe/LI_SESSION.bak'
