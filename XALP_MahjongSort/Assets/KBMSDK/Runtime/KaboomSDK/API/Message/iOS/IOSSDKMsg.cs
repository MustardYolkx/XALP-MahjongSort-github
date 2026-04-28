using System;

[Serializable]
public class FBLoginSuccMsg
{
    public int sdk_msg_code;
    public string facebook_user_id;
    public string facebook_token;
}

[Serializable]
public class FBLoginFailMsg
{
    public int sdk_msg_code;
    public string facebook_login_error;
}

[Serializable]
public class FBLoginCancelMsg
{
    public int sdk_msg_code;
    public string facebook_user_cancelled;
}

[Serializable]
public class IOSLoginSuccMsg
{
    public int sdk_msg_code;
    public string iOS_user_id;
    public string iOS_token;
    public string iOS_code;
    public string iOS_refresh_token;
}

[Serializable]
public class GuideLoginSuccMsg
{
    public int sdk_msg_code;
    public string guide_user_id;
}

[Serializable]
public class ADSuccMsg
{
    public int sdk_msg_code;
    public string ad_info_json;
    public float ad_revenue;
    public string ad_country_code;
}

[Serializable]
public class ADFailMsg
{
    public int sdk_msg_code;
    public string ad_unit_id;
}

[Serializable]
public class IAPServerVaildMsg
{
    public int sdk_msg_code;
    public string iap_transaction_id;
    public string iap_product_id;
    public string iap_bill_no;
}