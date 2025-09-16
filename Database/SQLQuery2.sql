INSERT INTO CORE_CFG_Parameters
    (ParameterGroupName, ParameterName, ParameterValue, ValueDataType, Description)
VALUES
    (
        'ABDM',
        'ABDM_Config',
        '{"clientId":"SBXID_009916",
		"clientSecret":"9b8c9994-e683-4af9-bc2c-7361f9f180c8",
		"tokenUrl":"https://dev.abdm.gov.in/api/hiecm/gateway/v3/sessions",
		"publicKeyUrl":"https://abhasbx.abdm.gov.in/abha/api/v3/profile/public/certificate",
		"abhaOTPrequestUrl":"https://abhasbx.abdm.gov.in/abha/api/v3/enrollment/request/otp",
		"abhaCreationUrl":"https://abhasbx.abdm.gov.in/abha/api/v3/enrollment/enrol/byAadhaar",
		"abhaLoginUrl":"https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify",
        "searchAbhaUrl":"https://abhasbx.abdm.gov.in/abha/api/v3/profile/account/abha/search",
        "abhaLoginOTPRequestUrl":"https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/request/otp"}',
        'JSON',
        'Configuration for ABDM integration'
    );
	
	
