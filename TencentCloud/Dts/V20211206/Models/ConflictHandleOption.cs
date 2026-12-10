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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class ConflictHandleOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Columns for conditional overwrite.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionColumn")]
        public string ConditionColumn{ get; set; }

        /// <summary>
        /// Condition coverage operation. Currently, only > is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionOperator")]
        public string ConditionOperator{ get; set; }

        /// <summary>
        /// Condition coverage priority processing. Supported types are >, <, and =.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionOrderInSrcAndDst")]
        public string ConditionOrderInSrcAndDst{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConditionColumn", this.ConditionColumn);
            this.SetParamSimple(map, prefix + "ConditionOperator", this.ConditionOperator);
            this.SetParamSimple(map, prefix + "ConditionOrderInSrcAndDst", this.ConditionOrderInSrcAndDst);
        }
    }
}

