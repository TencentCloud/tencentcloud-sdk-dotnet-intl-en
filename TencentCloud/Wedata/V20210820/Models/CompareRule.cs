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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class CompareRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Comparison Criteria List
        /// Note: This field may return null, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public CompareRuleItem[] Items{ get; set; }

        /// <summary>
        /// Default cycle of the periodic template, Unit: seconds
        /// Note: This field may return null, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleStep")]
        public ulong? CycleStep{ get; set; }

        /// <summary>
        /// o represents OR, a represents AND, numbers represent items' indices
        /// Note: This field may return null, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeExpression")]
        public string ComputeExpression{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
            this.SetParamSimple(map, prefix + "CycleStep", this.CycleStep);
            this.SetParamSimple(map, prefix + "ComputeExpression", this.ComputeExpression);
        }
    }
}

