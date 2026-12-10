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

    public class DataMaskStrategyInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Policy name. Required. It must be 1 to 128 characters in length and unique within the same project.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// List of masking rules for user groups. Required. It must contain at least one rule. Each rule describes the masking method for a user group.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Groups")]
        public DataMaskGroup[] Groups{ get; set; }

        /// <summary>
        /// Policy type. Required. It is directly passed through to DLC. Valid values: MASK_SHOW_FIRST_4 (retain the first four characters), MASK_SHOW_LAST_4 (retain the last four characters), MASK_HASH (hash masking), MASK_DATE_SHOW_YEAR (date masking retaining the year), MASK_NULL (set to NULL), and MASK_DEFAULT (default masking).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyType")]
        public string StrategyType{ get; set; }

        /// <summary>
        /// Policy description. Optional. It can contain up to 512 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyDesc")]
        public string StrategyDesc{ get; set; }

        /// <summary>
        /// Policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public string StrategyId{ get; set; }

        /// <summary>
        /// List of sensitive labels currently bound to the masking policy. Use case: In the table details pop-up, it displays "which sensitive labels are associated with this policy", and the frontend can show it on hover. Data source: meta_label_mask_policy_rel JOIN meta_biz_label in the catalog-manager domain, queried by policy_id. It is an empty array when no sensitive label is associated. Precondition: It is meaningful to query only when the parent ColumnInfo.DataMaskStrategyInfo is not empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public DataMaskLabelInfo[] Labels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamArrayObj(map, prefix + "Groups.", this.Groups);
            this.SetParamSimple(map, prefix + "StrategyType", this.StrategyType);
            this.SetParamSimple(map, prefix + "StrategyDesc", this.StrategyDesc);
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamArrayObj(map, prefix + "Labels.", this.Labels);
        }
    }
}

