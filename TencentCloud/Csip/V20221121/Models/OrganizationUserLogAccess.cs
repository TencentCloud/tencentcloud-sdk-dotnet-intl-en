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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class OrganizationUserLogAccess : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Account AppID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>Account Uin information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>Nickname.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>Department.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// <p>Join method.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JoinType")]
        public string JoinType{ get; set; }

        /// <summary>
        /// <p>List of enabled products.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductList")]
        public string[] ProductList{ get; set; }

        /// <summary>
        /// <p>Cloud account type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public ulong? CloudType{ get; set; }

        /// <summary>
        /// <p>Member ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// <p>Whether it is shared: 1 indicates shared, and 2 indicates not shared.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public long? IsShared{ get; set; }

        /// <summary>
        /// <p>Whether it is self-purchased: 1 indicates self-purchased, and 2 indicates not self-purchased.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

        /// <summary>
        /// <p>Version of the currently written log format. If no version is recorded, it is V1.</p>Valid values: V1: old version; V2: new version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// <p>Upgrade phase. If this parameter is empty, no upgrade is in progress, and the version during upgrade remains the current write version.</p>Valid values: Empty: Not upgrading; PREPARING: Creating resources of the new version; HANDOVER: Switching.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MigrationPhase")]
        public string MigrationPhase{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "JoinType", this.JoinType);
            this.SetParamArraySimple(map, prefix + "ProductList.", this.ProductList);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "MigrationPhase", this.MigrationPhase);
        }
    }
}

