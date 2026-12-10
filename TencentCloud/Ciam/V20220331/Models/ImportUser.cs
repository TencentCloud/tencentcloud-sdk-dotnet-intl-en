/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Ciam.V20220331.Models
{
    using System.Collections.Generic;

    public class ImportUser : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Username
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// Mobile number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNumber")]
        public string PhoneNumber{ get; set; }

        /// <summary>
        /// Email address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// ID card number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResidentIdentityCard")]
        public string ResidentIdentityCard{ get; set; }

        /// <summary>
        /// Nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// Address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// User group ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroup")]
        public string[] UserGroup{ get; set; }

        /// <summary>
        /// `qqOpenId` on QQ
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QqOpenId")]
        public string QqOpenId{ get; set; }

        /// <summary>
        /// `qqUnionId` on QQ
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QqUnionId")]
        public string QqUnionId{ get; set; }

        /// <summary>
        /// `wechatOpenId` on WeChat
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatOpenId")]
        public string WechatOpenId{ get; set; }

        /// <summary>
        /// `wechatUnionId` on WeChat
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatUnionId")]
        public string WechatUnionId{ get; set; }

        /// <summary>
        /// `alipayUserId` on Alipay
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlipayUserId")]
        public string AlipayUserId{ get; set; }

        /// <summary>
        /// WeCom user ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeComUserId")]
        public string WeComUserId{ get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Date of birth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthdate")]
        public string Birthdate{ get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Coordinate
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Locale")]
        public string Locale{ get; set; }

        /// <summary>
        /// Gender. Valid values: `MALE`, `FEMALE`, `UNKNOWN`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public string Gender{ get; set; }

        /// <summary>
        /// Identity verification method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityVerificationMethod")]
        public string IdentityVerificationMethod{ get; set; }

        /// <summary>
        /// Whether the identity is verified
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityVerified")]
        public bool? IdentityVerified{ get; set; }

        /// <summary>
        /// Job
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Job")]
        public string Job{ get; set; }

        /// <summary>
        /// Country/Region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nationality")]
        public string Nationality{ get; set; }

        /// <summary>
        /// Time zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Password ciphertext
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// Custom attribute
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomizationAttributes")]
        public MemberMap[] CustomizationAttributes{ get; set; }

        /// <summary>
        /// Password salt
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Salt")]
        public Salt Salt{ get; set; }

        /// <summary>
        /// Password encryption method. Valid values: `SHA1`, `BCRYPT`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordEncryptTypeEnum")]
        public string PasswordEncryptTypeEnum{ get; set; }

        /// <summary>
        /// Index field 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexedAttribute1")]
        public string IndexedAttribute1{ get; set; }

        /// <summary>
        /// Index field 2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexedAttribute2")]
        public string IndexedAttribute2{ get; set; }

        /// <summary>
        /// Index field 3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexedAttribute3")]
        public string IndexedAttribute3{ get; set; }

        /// <summary>
        /// Index field 4
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexedAttribute4")]
        public string IndexedAttribute4{ get; set; }

        /// <summary>
        /// Index field 5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexedAttribute5")]
        public string IndexedAttribute5{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "PhoneNumber", this.PhoneNumber);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "ResidentIdentityCard", this.ResidentIdentityCard);
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamArraySimple(map, prefix + "UserGroup.", this.UserGroup);
            this.SetParamSimple(map, prefix + "QqOpenId", this.QqOpenId);
            this.SetParamSimple(map, prefix + "QqUnionId", this.QqUnionId);
            this.SetParamSimple(map, prefix + "WechatOpenId", this.WechatOpenId);
            this.SetParamSimple(map, prefix + "WechatUnionId", this.WechatUnionId);
            this.SetParamSimple(map, prefix + "AlipayUserId", this.AlipayUserId);
            this.SetParamSimple(map, prefix + "WeComUserId", this.WeComUserId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Birthdate", this.Birthdate);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Locale", this.Locale);
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
            this.SetParamSimple(map, prefix + "IdentityVerificationMethod", this.IdentityVerificationMethod);
            this.SetParamSimple(map, prefix + "IdentityVerified", this.IdentityVerified);
            this.SetParamSimple(map, prefix + "Job", this.Job);
            this.SetParamSimple(map, prefix + "Nationality", this.Nationality);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamArrayObj(map, prefix + "CustomizationAttributes.", this.CustomizationAttributes);
            this.SetParamObj(map, prefix + "Salt.", this.Salt);
            this.SetParamSimple(map, prefix + "PasswordEncryptTypeEnum", this.PasswordEncryptTypeEnum);
            this.SetParamSimple(map, prefix + "IndexedAttribute1", this.IndexedAttribute1);
            this.SetParamSimple(map, prefix + "IndexedAttribute2", this.IndexedAttribute2);
            this.SetParamSimple(map, prefix + "IndexedAttribute3", this.IndexedAttribute3);
            this.SetParamSimple(map, prefix + "IndexedAttribute4", this.IndexedAttribute4);
            this.SetParamSimple(map, prefix + "IndexedAttribute5", this.IndexedAttribute5);
        }
    }
}

