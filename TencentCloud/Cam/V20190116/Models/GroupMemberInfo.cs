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

namespace TencentCloud.Cam.V20190116.Models
{
    using System.Collections.Generic;

    public class GroupMemberInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Sub-user UID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uid")]
        public ulong? Uid{ get; set; }

        /// <summary>
        /// Sub-user UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public ulong? Uin{ get; set; }

        /// <summary>
        /// Sub-user name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Mobile number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNum")]
        public string PhoneNum{ get; set; }

        /// <summary>
        /// Mobile number country/area code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CountryCode")]
        public string CountryCode{ get; set; }

        /// <summary>
        /// Whether the mobile phone has been verified. `0`: No; `1`: Yes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneFlag")]
        public ulong? PhoneFlag{ get; set; }

        /// <summary>
        /// Email address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// Whether the email has been verified. `0`: No; `1`: Yes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailFlag")]
        public ulong? EmailFlag{ get; set; }

        /// <summary>
        /// User type. `1`: Global collaborator; `2`: Project collaborator; `3`: Message recipient.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserType")]
        public ulong? UserType{ get; set; }

        /// <summary>
        /// Time policy created
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Whether the user is the primary message recipient. `0`: No; `1`: Yes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsReceiverOwner")]
        public ulong? IsReceiverOwner{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uid", this.Uid);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PhoneNum", this.PhoneNum);
            this.SetParamSimple(map, prefix + "CountryCode", this.CountryCode);
            this.SetParamSimple(map, prefix + "PhoneFlag", this.PhoneFlag);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "EmailFlag", this.EmailFlag);
            this.SetParamSimple(map, prefix + "UserType", this.UserType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "IsReceiverOwner", this.IsReceiverOwner);
        }
    }
}

