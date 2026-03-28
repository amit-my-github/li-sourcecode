exec msdb.dbo.rds_restore_database @restore_db_name='LI_TST',@s3_arn_to_restore_from='arn:aws:s3:::li-aws-t/backups/fe/mssql/LI_TST_20191121.bak'
