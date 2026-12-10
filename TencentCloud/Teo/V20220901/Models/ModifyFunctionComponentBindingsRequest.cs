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

    public class ModifyFunctionComponentBindingsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Zone ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// Function ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionId")]
        public string FunctionId{ get; set; }

        /// <summary>
        /// Operation type. Valid values:
        /// <li>bind: Bind a component;</li>
        /// <li>bind-override: Bind a component. If the binding already exists, it is a rebind action; otherwise, it is a bind action;</li>
        /// <li>unbind: Unbind a component;</li>
        /// <li>rebind: Reset the binding relationship. Clear all existing bindings and set to the passed-in bound list. If an empty list is passed in, all bindings are cleared.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// List of bound function components to manipulate. If Operation is rebind and an empty list is imported, it means clearing all bindings.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionComponentBindings")]
        public FunctionComponentBinding[] FunctionComponentBindings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "FunctionId", this.FunctionId);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamArrayObj(map, prefix + "FunctionComponentBindings.", this.FunctionComponentBindings);
        }
    }
}

