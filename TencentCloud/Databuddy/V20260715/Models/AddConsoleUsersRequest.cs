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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AddConsoleUsersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of role IDs, which can be obtained through the ListConsoleRoles API.</p><p>Valid values:</p><ul><li>2001: Console administrator</li><li>2002: Console member</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleIds")]
        public string[] RoleIds{ get; set; }

        /// <summary>
        /// <p>List of user UINs. A maximum of 100 UINs can be passed in at a time. Either this parameter or UserNames must be passed in. If both are passed in or neither is passed in, an error will be returned. Only accounts that already exist in CAM can be added.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserUins")]
        public string[] UserUins{ get; set; }

        /// <summary>
        /// <p>List of SSO account names for the roles to create. Either this parameter or UserUins must be passed in. If both are passed in or neither is passed in, an error will be returned.</p><p>Input limits: Letters, digits, and the characters +=,.@-_. A maximum of 64 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserNames")]
        public string[] UserNames{ get; set; }

        /// <summary>
        /// <p>Cam role ID</p><p>ID of the role whose identity provider type is SAML and that supports console login. You can call the GetRole API to obtain the Role ID: https://www.tencentcloud.com/document/product/598/36221?from_cn_redirect=1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CamRoleId")]
        public string CamRoleId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "RoleIds.", this.RoleIds);
            this.SetParamArraySimple(map, prefix + "UserUins.", this.UserUins);
            this.SetParamArraySimple(map, prefix + "UserNames.", this.UserNames);
            this.SetParamSimple(map, prefix + "CamRoleId", this.CamRoleId);
        }
    }
}

