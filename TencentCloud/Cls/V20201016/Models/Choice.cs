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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class Choice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>End flag, which can be stop, sensitive, or tool_calls.<br>stop indicates that the output ended normally.<br>sensitive indicates that the content failed security review.<br>tool_calls indicates a function call.</p><p>Note:<br>Some content may have been output, but the FinishReason value in a middle response segment is sensitive, indicating that the content failed security review. If your business scenario requires real-time text display, you need to withdraw the displayed content and replace it with a custom prompt, such as "I'm not able to answer this question. Let's talk about something else", to ensure the end-user experience.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishReason")]
        public string FinishReason{ get; set; }

        /// <summary>
        /// <p>Incremental return value, used for streaming calls.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Delta")]
        public Delta Delta{ get; set; }

        /// <summary>
        /// <p>Return value, used for non-streaming calls.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public Message Message{ get; set; }

        /// <summary>
        /// <p>Index value, used for streaming calls.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public long? Index{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FinishReason", this.FinishReason);
            this.SetParamObj(map, prefix + "Delta.", this.Delta);
            this.SetParamObj(map, prefix + "Message.", this.Message);
            this.SetParamSimple(map, prefix + "Index", this.Index);
        }
    }
}

