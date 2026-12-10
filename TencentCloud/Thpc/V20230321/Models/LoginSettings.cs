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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class LoginSettings : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance login password. Password complexity requirements vary with the operating system type, as detailed below: <br><li>For Linux instances, the password must be 8 to 30 characters long and contain at least two of the following types: lowercase letters [a-z], uppercase letters [A-Z], digits [0-9], and special characters [( ) ` ~ ! @ # $ % ^ & * - + = | { } [ ] : ; ' , . ? / ].</li><br><li>For Windows instances, the password must be 12 to 30 characters long and contain at least three of the following types: lowercase letters [a-z], uppercase letters [A-Z], digits [0-9], and special characters [( ) ` ~ ! @ # $ % ^ & * - + = | { } [ ] : ; ' , . ? /].</li><br><br>If this parameter is not specified, the system randomly generates a password and sends it to the user via internal message.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// Instance login key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyIds")]
        public string[] KeyIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamArraySimple(map, prefix + "KeyIds.", this.KeyIds);
        }
    }
}

