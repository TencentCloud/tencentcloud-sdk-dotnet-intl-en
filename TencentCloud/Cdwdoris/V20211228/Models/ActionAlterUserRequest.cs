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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class ActionAlterUserRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// User information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserInfo")]
        public UserInfo UserInfo{ get; set; }

        /// <summary>
        /// API type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiType")]
        public string ApiType{ get; set; }

        /// <summary>
        /// User permission type. 0: ordinary user; 1: administrator.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserPrivilege")]
        public long? UserPrivilege{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "UserInfo.", this.UserInfo);
            this.SetParamSimple(map, prefix + "ApiType", this.ApiType);
            this.SetParamSimple(map, prefix + "UserPrivilege", this.UserPrivilege);
        }
    }
}

