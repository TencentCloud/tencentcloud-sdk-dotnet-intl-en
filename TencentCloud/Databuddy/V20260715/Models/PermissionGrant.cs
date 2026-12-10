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

    public class PermissionGrant : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// User UIN or user group ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrincipalUin")]
        public string PrincipalUin{ get; set; }

        /// <summary>
        /// Reference: web_standard_enum.proto -> PrincipalType (User / Group / Owner).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrincipalType")]
        public string PrincipalType{ get; set; }

        /// <summary>
        /// Username or user group name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrincipalName")]
        public string PrincipalName{ get; set; }

        /// <summary>
        /// Reference: web_standard_enum.proto -> PermissionType (MANAGE / EDIT / RUN / VIEW / USE).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Permission")]
        public string Permission{ get; set; }

        /// <summary>
        /// Indicates whether it is inherited from the parent.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInherit")]
        public bool? IsInherit{ get; set; }

        /// <summary>
        /// Indicates whether it is the entity owner.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsOwner")]
        public bool? IsOwner{ get; set; }

        /// <summary>
        /// Indicates whether it is a system administrator.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAdmin")]
        public bool? IsAdmin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PrincipalUin", this.PrincipalUin);
            this.SetParamSimple(map, prefix + "PrincipalType", this.PrincipalType);
            this.SetParamSimple(map, prefix + "PrincipalName", this.PrincipalName);
            this.SetParamSimple(map, prefix + "Permission", this.Permission);
            this.SetParamSimple(map, prefix + "IsInherit", this.IsInherit);
            this.SetParamSimple(map, prefix + "IsOwner", this.IsOwner);
            this.SetParamSimple(map, prefix + "IsAdmin", this.IsAdmin);
        }
    }
}

