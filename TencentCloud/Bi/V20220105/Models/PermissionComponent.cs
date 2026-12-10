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

namespace TencentCloud.Bi.V20220105.Models
{
    using System.Collections.Generic;

    public class PermissionComponent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Permission value.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleId")]
        public string ModuleId{ get; set; }

        /// <summary>
        /// Availability.
        /// Valid values:.
        /// 
        /// - usable.
        /// - visible.
        /// - disabled: unavailable.
        /// - hidden: hide.
        /// 
        /// Default value: disabled.
        /// Example value: disabled.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeType")]
        public string IncludeType{ get; set; }

        /// <summary>
        /// Target upgrade version.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeVersionType")]
        public string UpgradeVersionType{ get; set; }

        /// <summary>
        /// Supplemental information.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tips")]
        public string Tips{ get; set; }

        /// <summary>
        /// Key for supplementary information.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TipsKey")]
        public string TipsKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModuleId", this.ModuleId);
            this.SetParamSimple(map, prefix + "IncludeType", this.IncludeType);
            this.SetParamSimple(map, prefix + "UpgradeVersionType", this.UpgradeVersionType);
            this.SetParamSimple(map, prefix + "Tips", this.Tips);
            this.SetParamSimple(map, prefix + "TipsKey", this.TipsKey);
        }
    }
}

