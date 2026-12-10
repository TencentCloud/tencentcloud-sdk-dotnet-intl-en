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

    public class DictDimensionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Associated standard dictionary code ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictCodeId")]
        public string DictCodeId{ get; set; }

        /// <summary>
        /// List of dictionary items (key-value mapping).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictItems")]
        public DictItem[] DictItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DictCodeId", this.DictCodeId);
            this.SetParamArrayObj(map, prefix + "DictItems.", this.DictItems);
        }
    }
}

