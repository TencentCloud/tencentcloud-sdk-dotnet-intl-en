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

    public class SyncAccessConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Account AppId.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>Account UIN.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>Account nickname.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>ID of the group member that the account belongs to.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// <p>Indicates whether log access is configured. It is considered configured if any product is configured.</p>Valid values: 0: Not configured; 1: Configured.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsConfig")]
        public long? IsConfig{ get; set; }

        /// <summary>
        /// <p>Indicates whether there is a topic being created. A change in the retention period is not considered as creation in progress.</p>Valid values: 0: No; 1: Yes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistCreating")]
        public long? ExistCreating{ get; set; }

        /// <summary>
        /// <p>Access configuration status by product. The product scope includes products that appear in this result.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductAccessStatus")]
        public ProductAccessStatus[] ProductAccessStatus{ get; set; }

        /// <summary>
        /// <p>Indicates whether the region is the same as that of the current account. Currently, this parameter always returns true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSameRegion")]
        public bool? IsSameRegion{ get; set; }

        /// <summary>
        /// <p>Version of the log format currently written. If no version is recorded, it is V1.</p>Valid values: V1: Legacy; V2: New.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// <p>Upgrade phase. If empty, no upgrade is in progress. During the upgrade, the version remains the current write version.</p>Valid values: Empty: No upgrade in progress; PREPARING: Creating resources of the new version; HANDOVER: Switching.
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
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamSimple(map, prefix + "IsConfig", this.IsConfig);
            this.SetParamSimple(map, prefix + "ExistCreating", this.ExistCreating);
            this.SetParamArrayObj(map, prefix + "ProductAccessStatus.", this.ProductAccessStatus);
            this.SetParamSimple(map, prefix + "IsSameRegion", this.IsSameRegion);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "MigrationPhase", this.MigrationPhase);
        }
    }
}

