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

    public class DataMaskGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Workgroup ID, corresponding to the WeData user group ID. Required. String type. Example value: "17738042827013749"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// Desensitization method (policy type). Required. Passed through directly to DLC. Valid values: MASK_SHOW_FIRST_4 (keep the first four characters), MASK_SHOW_LAST_4 (keep the last four characters), MASK_HASH (hash desensitization), MASK_DATE_SHOW_YEAR (date desensitization keeping the year), MASK_NULL (set to NULL), MASK_DEFAULT (default desensitization).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyType")]
        public string StrategyType{ get; set; }

        /// <summary>
        /// User group name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "StrategyType", this.StrategyType);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
        }
    }
}

