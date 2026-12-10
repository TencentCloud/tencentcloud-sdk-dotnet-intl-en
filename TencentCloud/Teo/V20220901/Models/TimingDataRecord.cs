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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class TimingDataRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Query the dimension value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TypeKey")]
        public string TypeKey{ get; set; }

        /// <summary>
        /// Detailed time series data of the <code>Integer</code> type. If the value type of the query metric is <code>Integer</code>, the corresponding time series data will be returned in this field.<br> **Note**: If the value type of the query metric is unclear, data will be returned in this field by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TypeValue")]
        public TimingTypeValue[] TypeValue{ get; set; }

        /// <summary>
        /// Detailed time series data of <code>Float</code> type. For metrics whose query metric value type is <code>Float</code>, the corresponding time series data is returned in this field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FloatTypeValue")]
        public FloatTimingTypeValue[] FloatTypeValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TypeKey", this.TypeKey);
            this.SetParamArrayObj(map, prefix + "TypeValue.", this.TypeValue);
            this.SetParamArrayObj(map, prefix + "FloatTypeValue.", this.FloatTypeValue);
        }
    }
}

