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

    public class ChatCompletionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Feature name</p><p>Valid values:</p><ul><li>text2sql: Intelligently generates search and analysis statements</li><li>text2insight: Intelligently analyzes log insights to identify root causes</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>Chat context information.<br>Description:</p><ol><li>The maximum length is 11 (5 rounds of historical conversation + the new user question), arranged in the array from oldest to newest by conversation time. If the length exceeds this limit, old conversation data will be discarded.</li><li>Valid values of Message.Role: user and assistant.<br>user and assistant must alternate, starting with a user question and ending with a user question. Content cannot be empty. Example of the Role order: [user assistant user assistant user ...].</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Messages")]
        public Message[] Messages{ get; set; }

        /// <summary>
        /// <p>Streaming call switch.<br>Description:</p><ol><li>If no value is passed, non-streaming call (false) is used by default.</li><li>In streaming call, results are returned incrementally via the SSE protocol (the return value is taken from Choices[n].Delta, and incremental data needs to be concatenated to obtain the complete result).</li><li>In non-streaming call:<br>The call method is the same as a normal HTTP request.<br>The API response takes a long time. If lower latency is required, it is recommended to set it to true.<br>The final result is returned only once (the return value is taken from Choices[n].Message).</li></ol><p>Note:</p><ol><li>When calling via SDK, streaming and non-streaming calls require different methods to obtain the return value. For details, refer to the comments or examples in the SDK (in the examples/cls/v20201016/ directory of the SDK code repository for each language).</li><li>Some content may have been output, but the FinishReason value in a middle response segment is sensitive, which indicates that the security review has not been passed. If the business scenario requires real-time text display, you need to withdraw the displayed content and customize a prompt instead, such as "I'm not able to answer this question. Let's change the topic", to ensure the terminal experience.</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stream")]
        public bool? Stream{ get; set; }

        /// <summary>
        /// <p>Additional metadata information. For example: [{&quot;Key&quot;:&quot;topic_id&quot;,&quot;Value&quot;:&quot;xxxxxxxx-xxxx&quot;},{&quot;Key&quot;:&quot;topic_region&quot;,&quot;Value&quot;:&quot;ap-guangzhou&quot;}]</p><p>It is recommended to pass metadata information as shown in the example, otherwise the results may be inaccurate. For example, for text2sql and text2insight, if topic_id and topic_region are not passed, accurate search statements cannot be generated based on the log topic index.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public MetadataItem[] Metadata{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamArrayObj(map, prefix + "Messages.", this.Messages);
            this.SetParamSimple(map, prefix + "Stream", this.Stream);
            this.SetParamArrayObj(map, prefix + "Metadata.", this.Metadata);
        }
    }
}

