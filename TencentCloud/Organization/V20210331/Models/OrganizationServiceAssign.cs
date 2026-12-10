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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class OrganizationServiceAssign : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Organization service ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public ulong? ServiceId{ get; set; }

        /// <summary>
        /// Organization service product name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// Specifies whether delegation is supported. Valid values: 1: yes; 2: no.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAssign")]
        public ulong? IsAssign{ get; set; }

        /// <summary>
        /// Organization service description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Number of delegated administrators.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberNum")]
        public string MemberNum{ get; set; }

        /// <summary>
        /// Help documentation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Document")]
        public string Document{ get; set; }

        /// <summary>
        /// Path to the console for organization service products.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsoleUrl")]
        public string ConsoleUrl{ get; set; }

        /// <summary>
        /// Whether to access the usage status. valid values: 1 (yes). 
        /// 2: no.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsUsageStatus")]
        public ulong? IsUsageStatus{ get; set; }

        /// <summary>
        /// Limit on the number of delegated administrators.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanAssignCount")]
        public ulong? CanAssignCount{ get; set; }

        /// <summary>
        /// Organization service product ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// Specifies whether organization service authorization is supported. Valid values: 1: yes; 2: no.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGrant")]
        public ulong? ServiceGrant{ get; set; }

        /// <summary>
        /// Specifies whether organization services are authorized. This field is valid when the value of ServiceGrant is 1. Valid values: Enabled: authorized; Disabled: not authorized. 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GrantStatus")]
        public string GrantStatus{ get; set; }

        /// <summary>
        /// Specifies whether the scope of delegated management can be set. Valid values: 1: yes; 2 no.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSetManagementScope")]
        public ulong? IsSetManagementScope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "IsAssign", this.IsAssign);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "MemberNum", this.MemberNum);
            this.SetParamSimple(map, prefix + "Document", this.Document);
            this.SetParamSimple(map, prefix + "ConsoleUrl", this.ConsoleUrl);
            this.SetParamSimple(map, prefix + "IsUsageStatus", this.IsUsageStatus);
            this.SetParamSimple(map, prefix + "CanAssignCount", this.CanAssignCount);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "ServiceGrant", this.ServiceGrant);
            this.SetParamSimple(map, prefix + "GrantStatus", this.GrantStatus);
            this.SetParamSimple(map, prefix + "IsSetManagementScope", this.IsSetManagementScope);
        }
    }
}

