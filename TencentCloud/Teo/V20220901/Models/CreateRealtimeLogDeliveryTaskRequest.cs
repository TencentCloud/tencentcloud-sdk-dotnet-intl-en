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

    public class CreateRealtimeLogDeliveryTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Site ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Data delivery region. Valid values: <ul><li>mainland: within the Chinese mainland;</li><li>overseas: global (excluding the Chinese mainland).</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// <p>Data delivery type. Valid values: <ul><li>l7-access-logs: L7 access logs;</li><li>application: L4 proxy logs;</li><li>function: edge function runtime logs;</li><li>web-attack: managed rule logs;</li></ul>The following log types are merged into l7-access-logs and no longer support new additions:</p><ul><li>domain: site acceleration logs;</li><li>web-rateLiming: rate limiting and CC attack defense logs;</li><li>web-rule: custom rule logs;</li><li>web-bot: Bot management logs.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public string LogType{ get; set; }

        /// <summary>
        /// <p>Name of the real-time log shipping task. It can contain digits, letters, hyphens (-), and underscores (_), and can contain up to 200 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>Type of the real-time log shipping task. Valid values: <ul><li>cls: Push to Tencent Cloud CLS;</li><li>custom_endpoint: Push to a custom HTTP(S) endpoint;</li><li>s3: Push to an S3-compatible object storage endpoint (compatible with the SigV4 authentication algorithm). This task type is not supported when <code>LogType = web-attack</code>;</li><li>aws_s3: Push to an AWS S3 bucket endpoint, authorized through an IAM role without long-term credentials. This applies only to AWS native S3;</li><li>log_analysis: Push to EdgeOne log analysis. This is supported only when <code>LogType = l7-access-logs</code> or <code>web-attack</code>.</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>List of entities corresponding to the real-time log shipping task. Valid value examples: <ul><li>L7 domain name: domain.example.com</li><li>L4 proxy instance: sid-2s69eb5wcms7</li><li>Edge function instance: test-zone-2mxigizoh9l9-1257626257</li></ul></p><p>For valid values, see <a href="https://www.tencentcloud.com/document/api/1552/103413?from_cn_redirect=1">DescribeL4Proxy</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityList")]
        public string[] EntityList{ get; set; }

        /// <summary>
        /// <p>List of preset fields to deliver. For valid values, see: <ul><li><a href="https://www.tencentcloud.com/document/product/1552/105791?from_cn_redirect=1">L7 access logs (site acceleration logs)</a></li><li><a href="https://www.tencentcloud.com/document/product/1552/105792?from_cn_redirect=1">L4 proxy logs</a></li><li><a href="https://www.tencentcloud.com/document/product/1552/115585?from_cn_redirect=1">Edge function runtime logs</a></li></ul></p><p>For valid values, see DescribeLogFields</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fields")]
        public string[] Fields{ get; set; }

        /// <summary>
        /// <p>List of custom fields to deliver. You can extract specified content from HTTP request headers, response headers, cookies, and request bodies.<br>Custom field names cannot be duplicated. Custom fields can be added only for L7 access logs (LogType= l7-access-logs or domain).<br>The number of custom fields that can be configured is subject to quota limits. If the quota is insufficient, [contact us](https://www.tencentcloud.com/zh/contact-us).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomFields")]
        public CustomField[] CustomFields{ get; set; }

        /// <summary>
        /// List of custom expression fields to deliver. You can customize the log field names and value expressions to deliver personalized real-time log content. For details, see [Custom log field expressions](https://www.tencentcloud.com/document/product/1552/105794?from_cn_redirect=1).<br>Custom fields can be added only for L7 access logs (LogType= l7-access-logs or domain).<br>The number of custom fields that can be configured is subject to quota limits. If the quota is insufficient, [contact us](https://www.tencentcloud.com/zh/contact-us).
        /// **Note**: If a field in CustomExpressionFields has the same name as a field in Fields or CustomFields, the value in CustomExpressionFields prevails.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomExpressionFields")]
        public CustomExpressionField[] CustomExpressionFields{ get; set; }

        /// <summary>
        /// <p>Filter criteria for log delivery. If not specified, all logs are delivered.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryConditions")]
        public DeliveryCondition[] DeliveryConditions{ get; set; }

        /// <summary>
        /// <p>Sampling ratio in per mille. Valid values: 1-1000. For example, 605 indicates a sampling ratio of 60.5%. If not specified, the sampling ratio is 100%.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sample")]
        public ulong? Sample{ get; set; }

        /// <summary>
        /// <p>Output format of log delivery. For details, see <a href="https://www.tencentcloud.com/document/product/1552/110448?from_cn_redirect=1">Custom log output format</a>. If not specified, the default format is used. The default format logic is as follows: <ul><li>When TaskType is custom_endpoint, the default format is an array of multiple JSON objects, each of which is a log;</li><li>When TaskType is s3 or aws_s3, the default format is JSON Lines;</li></ul>In particular, when TaskType is cls or log_analysis, the value of LogFormat.FormatType can only be json, and other parameters in LogFormat will be ignored. It is recommended not to pass LogFormat.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogFormat")]
        public LogFormat LogFormat{ get; set; }

        /// <summary>
        /// <p>CLS configuration. This parameter is required when TaskType is cls.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLS")]
        public CLSTopic CLS{ get; set; }

        /// <summary>
        /// <p>Configuration of the custom HTTP service. This parameter is required when TaskType is custom_endpoint.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomEndpoint")]
        public CustomEndpoint CustomEndpoint{ get; set; }

        /// <summary>
        /// <p>Configuration of the S3-compatible object storage (compatible with the SigV4 authentication algorithm). This parameter is required when TaskType is s3.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3")]
        public S3 S3{ get; set; }

        /// <summary>
        /// <p>Configuration of the AWS S3 object storage. IAM role authorization is used, eliminating the need for long-term keys. This applies only to AWS native S3. This parameter is required when TaskType is aws_s3.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AWSS3")]
        public AWSS3 AWSS3{ get; set; }

        /// <summary>
        /// <p>Configuration for delivering logs to the EdgeOne log store, which serves as the data source for <a href="https://www.tencentcloud.com/document/product/1552/124661?from_cn_redirect=1">EdgeOne log analysis</a>. This parameter is required when <code>TaskType</code> = <code>edgeone_logstore</code>.<br>The specified log store can be the log store of any site under the current account for which you have permissions. Cross-site log store delivery is allowed.<br>You can query the log stores you own through <code>DescribeLogStores</code>. Only log stores with the same <code>LogType</code> + <code>Area</code> as the current delivery task can be selected as the delivery target.<br>If no log store is available, create one through the <code>CreateLogStore</code> API first.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStoreDeliveryInfo")]
        public LogStoreDeliveryInfo LogStoreDeliveryInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamArraySimple(map, prefix + "EntityList.", this.EntityList);
            this.SetParamArraySimple(map, prefix + "Fields.", this.Fields);
            this.SetParamArrayObj(map, prefix + "CustomFields.", this.CustomFields);
            this.SetParamArrayObj(map, prefix + "CustomExpressionFields.", this.CustomExpressionFields);
            this.SetParamArrayObj(map, prefix + "DeliveryConditions.", this.DeliveryConditions);
            this.SetParamSimple(map, prefix + "Sample", this.Sample);
            this.SetParamObj(map, prefix + "LogFormat.", this.LogFormat);
            this.SetParamObj(map, prefix + "CLS.", this.CLS);
            this.SetParamObj(map, prefix + "CustomEndpoint.", this.CustomEndpoint);
            this.SetParamObj(map, prefix + "S3.", this.S3);
            this.SetParamObj(map, prefix + "AWSS3.", this.AWSS3);
            this.SetParamObj(map, prefix + "LogStoreDeliveryInfo.", this.LogStoreDeliveryInfo);
        }
    }
}

