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

namespace TencentCloud.Intlpartnersmgt.V20220928.Models
{
    using System.Collections.Generic;

    public class DescribeCustomerInfoData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Sub-Account uin.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerUin")]
        public string CustomerUin{ get; set; }

        /// <summary>
        /// Contact email.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// Contact phone number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// Remarks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mark")]
        public string Mark{ get; set; }

        /// <summary>
        /// Display name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Binding time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindTime")]
        public string BindTime{ get; set; }

        /// <summary>
        /// Account status.
        /// 0: normal.
        /// 1: forcibly mandatory (this function is not supported yet).
        /// 2: mandatory arrears. 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountStatus")]
        public string AccountStatus{ get; set; }

        /// <summary>
        /// Specifies the identity verification status.
        /// -999: account information not found.
        /// -1: file not uploaded.
        /// 0: pending review.
        /// Under review.
        /// Error in review: 2.
        /// 3: pass review.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthStatus")]
        public string AuthStatus{ get; set; }

        /// <summary>
        /// Real-Name type.
        /// -1: default value. no such information. 
        /// 0: personal type. 
        /// 1: enterprise type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public long? AuthType{ get; set; }

        /// <summary>
        /// Specifies the registration time of the cid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidRegisterTime")]
        public string CidRegisterTime{ get; set; }

        /// <summary>
        /// Specifies the registration time of the uin.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UinRegisterTime")]
        public string UinRegisterTime{ get; set; }

        /// <summary>
        /// Time when real-name authentication passed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthPassTime")]
        public string AuthPassTime{ get; set; }

        /// <summary>
        /// Whether there is consumption.
        /// 0: no consumption; 1: consumption.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasExpense")]
        public long? HasExpense{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CustomerUin", this.CustomerUin);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Mark", this.Mark);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "BindTime", this.BindTime);
            this.SetParamSimple(map, prefix + "AccountStatus", this.AccountStatus);
            this.SetParamSimple(map, prefix + "AuthStatus", this.AuthStatus);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamSimple(map, prefix + "CidRegisterTime", this.CidRegisterTime);
            this.SetParamSimple(map, prefix + "UinRegisterTime", this.UinRegisterTime);
            this.SetParamSimple(map, prefix + "AuthPassTime", this.AuthPassTime);
            this.SetParamSimple(map, prefix + "HasExpense", this.HasExpense);
        }
    }
}

