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

    public class TaskTypeProperty : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Attribute key. When used as an input parameter in TaskType, if this parameter is not passed or is empty, the attribute item is silently ignored by the server (no error is reported), which is equivalent to the attribute not being configured. For a list of valid PropertyKey values, see the description in TaskType.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PropertyKey")]
        public string PropertyKey{ get; set; }

        /// <summary>
        /// <p>Attribute value.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PropertyValue")]
        public string PropertyValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PropertyKey", this.PropertyKey);
            this.SetParamSimple(map, prefix + "PropertyValue", this.PropertyValue);
        }
    }
}

