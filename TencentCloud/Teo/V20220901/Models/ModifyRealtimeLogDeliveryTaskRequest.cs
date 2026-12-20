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

    public class ModifyRealtimeLogDeliveryTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Zone ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>ID of the real-time log shipping task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>Name of the real-time log shipping task. It can contain up to 200 characters, including digits, letters, hyphens (-), and underscores (_). If this parameter is not specified, the original configuration is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>Status of the real-time log shipping task. Valid values:</p><li>enabled: enabled;</li><li>disabled: disabled.</li>If this parameter is not specified, the original configuration is retained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryStatus")]
        public string DeliveryStatus{ get; set; }

        /// <summary>
        /// <p>List of entities (L7 domain names or L4 proxy instances) corresponding to a real-time log shipping task. Valid value examples:</p><li>L7 domain name: domain.example.com;</li><li>L4 proxy instance: sid-2s69eb5wcms7.</li>If this parameter is not specified, the original configuration is retained.<p>For valid values, see <a href="https://www.tencentcloud.com/document/api/1552/80690?from_cn_redirect=1">DescribeApplicationProxies</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityList")]
        public string[] EntityList{ get; set; }

        /// <summary>
        /// <p>List of preset fields to ship. If this parameter is not specified, the original configuration is retained.</p><p>For valid values, see DescribeLogFields</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fields")]
        public string[] Fields{ get; set; }

        /// <summary>
        /// <p>List of custom fields to ship. You can extract specified content from HTTP request headers, response headers, cookies, and request bodies.<br>Custom field names must be unique. Custom fields can be added only for L7 access logs (LogType=l7-access-logs or domain).<br>The number of custom fields that can be configured is subject to a quota limit. If the quota is insufficient, please [contact us](https://www.tencentcloud.com/online?from_cn_redirect=1-service?from=sales&amp;source=PRESALE).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomFields")]
        public CustomField[] CustomFields{ get; set; }

        /// <summary>
        /// <p>List of custom expression fields to ship. You can customize the field name and value expression for log push to implement personalized real-time log content push. For details, see [Custom log field expressions](https://www.tencentcloud.com/document/product/1552/105794?from_cn_redirect=1).<br>Custom fields can be added only for L7 access logs (LogType=l7-access-logs or domain).<br>The number of custom fields that can be configured is subject to a quota limit. If the quota is insufficient, please [contact us](https://www.tencentcloud.com/online?from_cn_redirect=1-service?from=sales&amp;source=PRESALE).<br>**Note**: If a field in CustomExpressionFields has the same name as a field in Fields or CustomFields, the value in CustomExpressionFields takes precedence.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomExpressionFields")]
        public CustomExpressionField[] CustomExpressionFields{ get; set; }

        /// <summary>
        /// <p>Filter criteria for log shipping. If this parameter is not specified, all logs are shipped.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryConditions")]
        public DeliveryCondition[] DeliveryConditions{ get; set; }

        /// <summary>
        /// <p>Sampling rate in per mille. Valid range: 1-1000. For example, 605 indicates a sampling rate of 60.5%. If this parameter is not specified, the original configuration is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sample")]
        public ulong? Sample{ get; set; }

        /// <summary>
        /// <p>Output format of log shipping. For details, see <a href="https://www.tencentcloud.com/document/product/1552/110448?from_cn_redirect=1">Custom log output format</a>. If this parameter is not specified, the default format is used. The default format logic is as follows:<ul><li>When TaskType is custom_endpoint, the default format is an array of multiple JSON objects, each of which is a log;</li><li>When TaskType is s3, the default format is JSON Lines;</li></ul>In particular, when TaskType is cls or log_analysis, the value of LogFormat.FormatType can only be json, and other parameters in LogFormat will be ignored. It is recommended not to pass in LogFormat.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogFormat")]
        public LogFormat LogFormat{ get; set; }

        /// <summary>
        /// <p>Configuration information of the custom HTTP service. If this parameter is not specified, the original configuration is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomEndpoint")]
        public CustomEndpoint CustomEndpoint{ get; set; }

        /// <summary>
        /// <p>Configuration information of the S3-compatible object storage (compatible with the SigV4 authentication algorithm). If this parameter is not specified, the original configuration is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3")]
        public S3 S3{ get; set; }

        /// <summary>
        /// <p>Configuration information of the AWS S3 object storage. If this parameter is not specified, the original configuration is retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AWSS3")]
        public AWSS3 AWSS3{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "DeliveryStatus", this.DeliveryStatus);
            this.SetParamArraySimple(map, prefix + "EntityList.", this.EntityList);
            this.SetParamArraySimple(map, prefix + "Fields.", this.Fields);
            this.SetParamArrayObj(map, prefix + "CustomFields.", this.CustomFields);
            this.SetParamArrayObj(map, prefix + "CustomExpressionFields.", this.CustomExpressionFields);
            this.SetParamArrayObj(map, prefix + "DeliveryConditions.", this.DeliveryConditions);
            this.SetParamSimple(map, prefix + "Sample", this.Sample);
            this.SetParamObj(map, prefix + "LogFormat.", this.LogFormat);
            this.SetParamObj(map, prefix + "CustomEndpoint.", this.CustomEndpoint);
            this.SetParamObj(map, prefix + "S3.", this.S3);
            this.SetParamObj(map, prefix + "AWSS3.", this.AWSS3);
        }
    }
}

