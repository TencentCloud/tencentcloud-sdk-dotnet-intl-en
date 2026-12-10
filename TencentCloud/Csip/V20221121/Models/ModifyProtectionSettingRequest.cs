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

    public class ModifyProtectionSettingRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Asset type
        /// - CWP host security asset
        /// - TCSS_HOST container host node
        /// -TCSS_EKS container super node
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// Protection configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public ModifyProtectionSetting[] Config{ get; set; }

        /// <summary>
        /// Whether to include all. This field must be used in conjunction with Filters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsALL")]
        public bool? IsALL{ get; set; }

        /// <summary>
        /// Filter parameter. This parameter takes effect when IsALL is set to true, indicating that the filtered results apply to Config.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filters[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamArrayObj(map, prefix + "Config.", this.Config);
            this.SetParamSimple(map, prefix + "IsALL", this.IsALL);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

