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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class AllNodeResourceSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Description of Master node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterResourceSpec")]
        public NodeResourceSpec MasterResourceSpec{ get; set; }

        /// <summary>
        /// Description of Core node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoreResourceSpec")]
        public NodeResourceSpec CoreResourceSpec{ get; set; }

        /// <summary>
        /// Description of Task node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskResourceSpec")]
        public NodeResourceSpec TaskResourceSpec{ get; set; }

        /// <summary>
        /// Description of Common node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommonResourceSpec")]
        public NodeResourceSpec CommonResourceSpec{ get; set; }

        /// <summary>
        /// Number of Master nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterCount")]
        public long? MasterCount{ get; set; }

        /// <summary>
        /// Number of Core nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoreCount")]
        public long? CoreCount{ get; set; }

        /// <summary>
        /// Number of Task nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCount")]
        public long? TaskCount{ get; set; }

        /// <summary>
        /// Number of Common nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommonCount")]
        public long? CommonCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "MasterResourceSpec.", this.MasterResourceSpec);
            this.SetParamObj(map, prefix + "CoreResourceSpec.", this.CoreResourceSpec);
            this.SetParamObj(map, prefix + "TaskResourceSpec.", this.TaskResourceSpec);
            this.SetParamObj(map, prefix + "CommonResourceSpec.", this.CommonResourceSpec);
            this.SetParamSimple(map, prefix + "MasterCount", this.MasterCount);
            this.SetParamSimple(map, prefix + "CoreCount", this.CoreCount);
            this.SetParamSimple(map, prefix + "TaskCount", this.TaskCount);
            this.SetParamSimple(map, prefix + "CommonCount", this.CommonCount);
        }
    }
}

