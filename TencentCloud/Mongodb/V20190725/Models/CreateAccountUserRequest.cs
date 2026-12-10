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

namespace TencentCloud.Mongodb.V20190725.Models
{
    using System.Collections.Generic;

    public class CreateAccountUserRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID. For example, cmgo-p8vn****. Log in to the [TencentDB for MongoDB console](https://console.cloud.tencent.com/MongoDB), and copy the instance ID from the instance list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// New account name. The format requirements are as follows:
        /// - The value range for the character length is [1, 64].
        /// - Allowed characters include uppercase letters, lowercase letters, digits (1–9), underscores (\_), and hyphens (-).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// New account password. The password complexity requirements are as follows:
        /// - The value range for the character length is [8, 32].
        /// - It should include at least two of the following: letters, digits, and special characters (the exclamation mark (!), at sign (@), number sign (#), percent sign (%), caret (^), asterisk (*), parentheses (), and underscore (_)).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// Password corresponding to the mongouser account. mongouser is the default account of the system; it indicates the password set during instance creation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MongoUserPassword")]
        public string MongoUserPassword{ get; set; }

        /// <summary>
        /// Account remarks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserDesc")]
        public string UserDesc{ get; set; }

        /// <summary>
        /// Read/Write permission information of the account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthRole")]
        public Auth[] AuthRole{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "MongoUserPassword", this.MongoUserPassword);
            this.SetParamSimple(map, prefix + "UserDesc", this.UserDesc);
            this.SetParamArrayObj(map, prefix + "AuthRole.", this.AuthRole);
        }
    }
}

